class Solution {
    public int[] secondGreaterElement(int[] nums) {
        int n = nums.length;
        int[] answer = new int[n];
        java.util.Arrays.fill(answer, -1);
        int[] waitingFirst = new int[n];
        int firstSize = 0;
        int[] waitingSecond = new int[n];
        int secondSize = 0;
        int[] moved = new int[n];
        for (int i = 0; i < n; i++) {
            int x = nums[i];
            while (secondSize > 0 && nums[waitingSecond[secondSize - 1]] < x) {
                int j = waitingSecond[--secondSize];
                answer[j] = x;
            }
            int movedCount = 0;
            while (firstSize > 0 && nums[waitingFirst[firstSize - 1]] < x) {
                moved[movedCount++] = waitingFirst[--firstSize];
            }
            for (int k = movedCount - 1; k >= 0; k--) {
                waitingSecond[secondSize++] = moved[k];
            }
            waitingFirst[firstSize++] = i;
        }
        return answer;
    }
}
