class Solution {
    public boolean containsPattern(int[] arr, int m, int k) {
        int length = m * k;
        for (int start = 0; start + length <= arr.length; start++) {
            boolean repeats = true;
            for (int j = 0; j < length; j++) {
                int place = start + j;
                int want = arr[start + j % m]; // the same spot in the first copy of the block
                if (arr[place] != want) {
                    repeats = false;
                    break;
                }
            }
            if (repeats) {
                return true;
            }
        }
        return false;
    }
}
