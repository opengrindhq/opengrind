class Solution {
    public int lastIndex(int[] arr, int x) {
        int latest = -1;  // the latest match so far; -1 means none yet
        for (int i = 0; i < arr.length; i++) {
            if (arr[i] == x) latest = i;  // later than any match before it
        }
        return latest;
    }
}
