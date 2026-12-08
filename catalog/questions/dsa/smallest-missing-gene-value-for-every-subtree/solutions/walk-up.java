class Solution {
    public int[] smallestMissingValueSubtree(int[] parents, int[] nums) {
        int n = parents.length;
        int[] answers = new int[n];
        Arrays.fill(answers, 1);
        int start = -1;
        for (int person = 0; person < n; person++) {
            if (nums[person] == 1) start = person;
        }
        if (start == -1) return answers;

        List<List<Integer>> children = new ArrayList<>();
        for (int person = 0; person < n; person++) children.add(new ArrayList<>());
        for (int person = 1; person < n; person++) children.get(parents[person]).add(person);

        boolean[] collected = new boolean[n + 2];
        int missing = 1;
        int node = start, cameFrom = -1;
        while (node != -1) {
            mark(collected, nums[node], n);
            for (int other : children.get(node)) {
                if (other == cameFrom) continue;
                Deque<Integer> stack = new ArrayDeque<>();
                stack.push(other);
                while (!stack.isEmpty()) {
                    int person = stack.pop();
                    mark(collected, nums[person], n);
                    for (int below : children.get(person)) stack.push(below);
                }
            }
            while (collected[missing]) missing++;
            answers[node] = missing;
            cameFrom = node;
            node = parents[node];
        }
        return answers;
    }

    private static void mark(boolean[] collected, int value, int n) {
        if (value <= n + 1) collected[value] = true;
    }
}
