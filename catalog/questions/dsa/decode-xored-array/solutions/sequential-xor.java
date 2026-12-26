class Solution {
    public int[] decode(int[] encoded, int first) {
        int[] arr = new int[encoded.length + 1];
        arr[0] = first;
        for (int i = 0; i < encoded.length; i++) {
            // x is previous ^ element, so XORing it with previous leaves element.
            int x = encoded[i];
            int previous = arr[i];
            int element = previous ^ x;
            arr[i + 1] = element;
        }
        return arr;
    }
}
