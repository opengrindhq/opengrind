class Solution {
    public int[] findLonely(int[] nums) {
        Map<Integer, Integer> counts = new HashMap<>();
        for (int x : nums) {
            int seen = counts.getOrDefault(x, 0) + 1;
            counts.put(x, seen);
        }
        List<Integer> lonely = new ArrayList<>();
        for (int value : counts.keySet()) {
            int copies = counts.get(value);
            int below = value - 1;
            int above = value + 1;
            if (copies == 1 && !counts.containsKey(below) && !counts.containsKey(above)) {
                lonely.add(value);
            }
        }
        int[] answer = new int[lonely.size()];
        for (int i = 0; i < answer.length; i++) {
            answer[i] = lonely.get(i);
        }
        return answer;
    }
}
