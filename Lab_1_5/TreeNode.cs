namespace Lab_1_5
{
    internal class TreeNode
    {
        public TreeNode? Left { get; set; } 
        public TreeNode? Right { get; set; }

        public int Weight { get; set; }

        public long WeightTree()
        {
            return
                (long)Weight +
                (Left != null ? Left.WeightTree() : 0) +
                (Right != null ? Right.WeightTree() : 0);
        }

        public async Task<long> WeightTreeMulti(int level = 8)
        {
            if (level <= 0)
                return WeightTree();

            int newLevel = level - 1;

            Task<long>? leftTask = null;
            Task<long>? rightTask = null;

            if (Left != null)
                leftTask = Task.Run(() => Left.WeightTreeMulti(newLevel));

            if (Right != null)
                rightTask = Task.Run(() => Right.WeightTreeMulti(newLevel));

            long leftResult = leftTask != null ? await leftTask : 0;
            long rightResult = rightTask != null ? await rightTask : 0;

            return (long)Weight + leftResult + rightResult;
        }
    }
}
