namespace Lab_1_5
{
    internal class TreeNodeBuilder(Random random)
    {
        private readonly Random _random = random ?? throw new ArgumentNullException(nameof(random));

        public long TotalWeight { get; private set; }

        public TreeNodeBuilder() : this(new Random()) { }

        public TreeNode BuildRandomTree(int level)
        {
            if (level <= 0)
                throw new ArgumentOutOfRangeException(nameof(level), "Глубина дерева должна быть больше 0.");

            TotalWeight = 0;

            var root = new TreeNode();
            CreateRandomTree(root, level);

            return root;
        }

        private void CreateRandomTree(TreeNode node, int level)
        {
            node.Left = new TreeNode();
            node.Right = new TreeNode();

            node.Weight = _random.Next(100);
            TotalWeight += node.Weight;

            level--;

            if (level == 0)
            {
                node.Left.Weight = _random.Next(100);
                node.Right.Weight = _random.Next(100);

                TotalWeight += node.Left.Weight;
                TotalWeight += node.Right.Weight;

                return;
            }

            CreateRandomTree(node.Left, level);
            CreateRandomTree(node.Right, level);
        }
    }
}