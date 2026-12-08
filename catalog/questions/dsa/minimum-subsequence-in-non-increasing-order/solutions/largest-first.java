class Solution {
    public int[] minSubsequence(int[] nums) {
        int total = 0;
        for (int value : nums) {
            total += value;
        }
        int[] ordered = nums.clone();
        Arrays.sort(ordered);
        List<Integer> picked = new ArrayList<>();
        int running = 0;
        for (int i = ordered.length - 1; i >= 0; i--) {
            picked.add(ordered[i]);
            running += ordered[i];
            if (running > total - running) {
                break;
            }
        }
        int[] answer = new int[picked.size()];
        for (int i = 0; i < answer.length; i++) {
            answer[i] = picked.get(i);
        }
        return answer;
    }
}
