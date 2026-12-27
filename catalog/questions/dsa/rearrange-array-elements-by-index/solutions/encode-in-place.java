class Solution {
    public void rearrangeByIndex(int[] arr) {
        int n = arr.length;
        // Each slot becomes its old value plus n times its new value.
        for (int i = 0; i < n; i++) {
            int named = arr[i];
            // The remainder by n is the old value, even in a slot that has already changed.
            int newValue = arr[named] % n;
            int both = named + n * newValue;
            arr[i] = both;
        }
        // Dividing by n drops the old value and leaves the new one.
        for (int i = 0; i < n; i++) {
            arr[i] /= n;
        }
    }
}
