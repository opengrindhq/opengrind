class Solution {
    public int mostFrequentEven(int[] nums) {
        int[] sortedNums = nums.clone();
        Arrays.sort(sortedNums);
        int bestVal = -1;
        int bestCount = 0;
        int i = 0;
        int n = sortedNums.length;
        while (i < n) {
            int val = sortedNums[i];
            if (val % 2 != 0) {
                i++;
                continue;
            }
            int j = i;
            while (j < n && sortedNums[j] == val) {
                j++;
            }
            int count = j - i;
            if (count > bestCount) {
                bestCount = count;
                bestVal = val;
            }
            i = j;
        }
        return bestVal;
    }
}
