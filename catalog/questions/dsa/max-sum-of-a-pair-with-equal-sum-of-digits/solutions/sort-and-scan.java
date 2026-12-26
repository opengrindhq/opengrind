class Solution {
    public int maximumSum(int[] nums) {
        int[] ordered = nums.clone();
        Arrays.sort(ordered);  // smallest first, so the loop walks it from the end
        Map<Integer, Integer> firstOfSum = new HashMap<>();
        int answer = -1;
        for (int i = ordered.length - 1; i >= 0; i--) {
            int x = ordered[i];
            int s = 0;
            for (int v = x; v > 0; v /= 10) s += v % 10;
            if (firstOfSum.containsKey(s)) {
                int largest = firstOfSum.get(s);  // the first number seen with this sum is its largest
                int total = largest + x;
                answer = Math.max(answer, total);
            } else {
                firstOfSum.put(s, x);
            }
        }
        return answer;
    }
}
