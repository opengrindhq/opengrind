class Solution {
    public int[] smallestMissingValueSubtree(int[] parents, int[] nums) {
        int n = parents.length;
        List<List<Integer>> children = new ArrayList<>();
        for (int person = 0; person < n; person++) children.add(new ArrayList<>());
        for (int child = 1; child < n; child++) children.get(parents[child]).add(child);

        int[] answers = new int[n];
        for (int person = 0; person < n; person++) {
            Set<Integer> collected = new HashSet<>();
            Deque<Integer> stack = new ArrayDeque<>();
            stack.push(person);
            while (!stack.isEmpty()) {
                int member = stack.pop();
                collected.add(nums[member]);
                for (int below : children.get(member)) stack.push(below);
            }
            int missing = 1;
            while (collected.contains(missing)) missing++;
            answers[person] = missing;
        }
        return answers;
    }
}
