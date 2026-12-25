class Solution {
    public int[] findArray(int[] pref) {
        int[] arr = new int[pref.length];
        for (int i = 0; i < pref.length; i++) {
            // XOR every element found so far, then pick the element that turns that value into pref[i].
            int running = 0;
            for (int j = 0; j < i; j++) {
                running ^= arr[j];
            }
            int element = pref[i] ^ running;
            arr[i] = element;
        }
        return arr;
    }
}
