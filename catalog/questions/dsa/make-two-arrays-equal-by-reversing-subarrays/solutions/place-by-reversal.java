class Solution {
    public boolean canBeEqual(int[] target, int[] arr) {
        int[] items = arr.clone();
        int n = items.length;
        for (int start = 0; start < n; start++) {
            int wanted = target[start];
            int found = start;
            while (found < n - 1 && items[found] != wanted) found++;
            if (items[found] != wanted) return false; // a reversal never makes a value that isn't there
            // The run from start to found ends with the wanted value, so reversing it puts that value first.
            for (int left = start, right = found; left < right; left++, right--) {
                int held = items[left];
                items[left] = items[right];
                items[right] = held;
            }
        }
        return true;
    }
}
