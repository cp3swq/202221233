using System;
using System.Collections.Generic;
using System.Linq;

#region 枚举
enum ItemType { Novel, Magazine, TextBook }
#endregion

#region 抽象基类
abstract class LibraryItem
{
    public int Id { get; }
    public string Title { get; }
    public ItemType Type { get; }

    protected LibraryItem(int id, string title, ItemType type)
    {
        Id = id;
        Title = title;
        Type = type;
    }

    public abstract string GetDetails();
}
#endregion

#region 具体条目
class Novel : LibraryItem
{
    public string Author { get; }
    public Novel(int id, string title, string author)
        : base(id, title, ItemType.Novel) => Author = author;

    public override string GetDetails() => $"Novel: {Title}, Author: {Author}";
}

class Magazine : LibraryItem
{
    public int IssueNumber { get; }
    public Magazine(int id, string title, int issue)
        : base(id, title, ItemType.Magazine) => IssueNumber = issue;

    public override string GetDetails() => $"Magazine: {Title}, Issue #{IssueNumber}";
}

class TextBook : LibraryItem
{
    public string Publisher { get; }
    public TextBook(int id, string title, string publisher)
        : base(id, title, ItemType.TextBook) => Publisher = publisher;

    public override string GetDetails() => $"TextBook: {Title}, Publisher: {Publisher}";
}
#endregion

#region 会员（Task 5 补全提示）
class Member
{
    public string Name { get; }
    private readonly List<LibraryItem> _borrowed = new();

    public Member(string name) => Name = name;

    public string BorrowItem(LibraryItem item)
    {
        if (_borrowed.Count >= 3)
            return "You cannot borrow more than 3 items.";

        _borrowed.Add(item);
        return $"{item.Title} has been added to alice's list of borrowed books.";
    }

    public string ReturnItem(LibraryItem item)
    {
        if (_borrowed.Remove(item))
            return $"{item.Title} has been successfully returned.";
        return "That item was not in the list of borrowed items.";
    }

    public IReadOnlyList<LibraryItem> GetBorrowedItems() => _borrowed;
}
#endregion

#region 图书馆管理
class LibraryManager
{
    private readonly List<LibraryItem> _catalog = new();
    private readonly List<Member> _members = new();

    public void AddItem(LibraryItem item) => _catalog.Add(item);
    public void RegisterMember(Member m) => _members.Add(m);

    public void ShowCatalog()
    {
        foreach (var item in _catalog)
            Console.WriteLine(item.GetDetails());
    }

    public LibraryItem? FindItemById(int id) => _catalog.Find(i => i.Id == id);
    public Member? FindMemberByName(string name) => _members.Find(m => m.Name == name);
}
#endregion

#region 主程序（含归还演示）
class Program
{
    static void Main()
    {
        var lib = new LibraryManager();

        // 添加馆藏
        lib.AddItem(new Novel(1, "The Hobbit", "J.R.R. Tolkien"));
        lib.AddItem(new Magazine(2, "National Geographic", 202));
        lib.AddItem(new TextBook(3, "Clean Code", "Prentice Hall"));

        // 注册会员
        var alice = new Member("Alice");
        var bob = new Member("Bob");
        lib.RegisterMember(alice);
        lib.RegisterMember(bob);

        // 显示馆藏
        lib.ShowCatalog();

        // Alice 借 3 本
        for (int id = 1; id <= 3; id++)
        {
            var item = lib.FindItemById(id);
            if (item != null) Console.WriteLine(alice.BorrowItem(item));
        }

        // 归还第 2 本
        var mag = lib.FindItemById(2);
        Console.WriteLine(alice.ReturnItem(mag));

        // 再借第 4 本，应成功
        var newNovel = new Novel(4, "1984", "George Orwell");
        lib.AddItem(newNovel);
        Console.WriteLine(alice.BorrowItem(newNovel));

        // 尝试归还一本根本没借过的
        var notBorrowed = new Novel(99, "Unknown", "X");
        Console.WriteLine(alice.ReturnItem(notBorrowed));
    }
}
#endregion
