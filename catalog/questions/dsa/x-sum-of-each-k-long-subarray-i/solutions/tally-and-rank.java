class Solution {
    public int[] findXSum(int[] nums, int k, int x) {
        int windows = nums.length - k + 1;
        int[] answer = new int[windows];
        for (int start = 0; start < windows; start++) {
            Map<Integer, Integer> counts = new HashMap<>();
            for (int i = start; i < start + k; i++) {
                counts.merge(nums[i], 1, Integer::sum);
            }
            List<Integer> ranked = new ArrayList<>(counts.keySet());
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
