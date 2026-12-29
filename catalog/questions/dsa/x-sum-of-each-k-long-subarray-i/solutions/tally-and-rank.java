class Solution {
    public int[] findXSum(int[] nums, int k, int x) {
        int[] answer = new int[nums.length - k + 1];
        for (int start = 0; start < answer.length; start++) {
            Map<Integer, Integer> counts = new HashMap<>();
            for (int i = start; i < start + k; i++) {
                int value = nums[i];
                int copies = counts.getOrDefault(value, 0) + 1;
                counts.put(value, copies);
            }
            List<Integer> ranked = new ArrayList<>(counts.keySet());
            // Higher count first; on a tie, the bigger value first.
            ranked.sort((a, b) -> {
                int countA = counts.get(a);
                int countB = counts.get(b);
                return countA != countB ? countB - countA : b - a;
            });
            int total = 0;
            for (int i = 0; i < Math.min(x, ranked.size()); i++) {
                int value = ranked.get(i);
                total += value * counts.get(value);
            }
            answer[start] = total;
        }
        return answer;
    }
}
