class Solution {
    public void rearrangeByIndex(int[] arr) {
        // Keep every old value safe before anything is overwritten.
        int[] old = arr.clone();
        for (int i = 0; i < arr.length; i++) {
            int named = old[i];
            arr[i] = old[named];
        }
    }
}
