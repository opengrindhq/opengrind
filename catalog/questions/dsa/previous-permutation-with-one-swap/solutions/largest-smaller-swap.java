class Solution {
    public int[] prevPermOpt1(int[] arr) {
        int n = arr.length;
        // The last drop: everything after this place is in order.
        int i = n - 2;
        while (i >= 0 && arr[i] <= arr[i + 1]) i--;
        if (i < 0) return arr.clone();
        // The rightmost value below arr[i], then the leftmost copy of it.
        int j = n - 1;
        while (arr[j] >= arr[i]) j--;
        while (j - 1 > i && arr[j - 1] == arr[j]) j--;
        int[] result = arr.clone();
        int tmp = result[i];
        result[i] = result[j];
        result[j] = tmp;
        return result;
    }
}
