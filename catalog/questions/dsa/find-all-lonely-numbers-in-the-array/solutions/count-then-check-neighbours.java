class Solution {
    public int[] findLonely(int[] nums) {
        Map<Integer, Integer> counts = new HashMap<>();
        for (int x : nums) {
            counts.merge(x, 1, Integer::sum);
        }
        List<Integer> lonely = new ArrayList<>();
        for (Map.Entry<Integer, Integer> entry : counts.entrySet()) {
            int x = entry.getKey();
            if (entry.getValue() == 1 && !counts.containsKey(x - 1) && !counts.containsKey(x + 1)) {
                lonely.add(x);
            }
        }
        int[] answer = new int[lonely.size()];
        for (int i = 0; i < answer.length; i++) {
            answer[i] = lonely.get(i);
        }
        return answer;
    }
}
