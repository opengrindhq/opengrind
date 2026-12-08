class Solution {
    public int findSpecialInteger(int[] arr) {
        int run = arr.length / 4 + 1;
        for (int i = 0; i + run <= arr.length; i++) {
            if (arr[i] == arr[i + run - 1]) return arr[i];
        }
        return -1;
    }
}
