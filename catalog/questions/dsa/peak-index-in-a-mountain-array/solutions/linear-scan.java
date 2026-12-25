class Solution {
    public int peakIndexInMountainArray(int[] arr) {
        for (int i = 0; i < arr.length - 1; i++) {
            int value = arr[i], after = arr[i + 1];
            if (value > after) return i;  // the first fall: the list climbed all the way to here
        }
        return arr.length - 1;  // never reached on a mountain
    }
}
