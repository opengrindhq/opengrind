class Solution {
    public int maximumSum(int[] nums) {
        Map<Integer, List<Integer>> topTwo = new HashMap<>();
        int answer = -1;
        for (int x : nums) {
            int s = 0;
            for (int v = x; v > 0; v /= 10) s += v % 10;
            List<Integer> group = topTwo.computeIfAbsent(s, k -> new ArrayList<>());
            group.add(x);
            group.sort(Comparator.reverseOrder());
            if (group.size() > 2) group.remove(group.size() - 1);
            if (group.size() == 2) answer = Math.max(answer, group.get(0) + group.get(1));
        }
        return answer;
    }
}
