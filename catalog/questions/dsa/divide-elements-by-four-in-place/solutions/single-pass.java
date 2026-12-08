class Solution {
    public void divideByFourInPlace(int[] arr) {
        for (int i = 0; i < arr.length; i++) {
            int q = arr[i] / 4;
            arr[i] = q > 0 ? q : -1;
        }
    }
}
