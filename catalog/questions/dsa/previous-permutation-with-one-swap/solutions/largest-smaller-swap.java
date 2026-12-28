class Solution {
    public int[] prevPermOpt1(int[] arr) {
        int last = arr.length - 1;
        int tail = last;  // from tail to the end, the values never fall
        int i = tail - 1;
        while (i >= 0 && arr[i] <= arr[tail]) {
            tail = i;
            i--;
        }
        if (i < 0) return arr.clone();  // no value has a smaller one after it
        // The tail is in order, so the first value below arr[i] from the right is the largest one below it.
        int j = last;
        while (arr[j] >= arr[i]) j--;
        int lower = arr[j];
        // Take the leftmost copy: it puts the bigger value further forward.
        while (j > tail && arr[j - 1] == lower) j--;
        int[] result = arr.clone();
        result[i] = arr[j];
        result[j] = arr[i];
        return result;
    }
}
