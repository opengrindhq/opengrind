class Solution {
    public int[] sortByDistance(int[] arr, int m) {
        Integer[] boxed = new Integer[arr.length];
        for (int i = 0; i < arr.length; i++) boxed[i] = arr[i];
        Arrays.sort(boxed, (a, b) -> Integer.compare(Math.abs(a - m), Math.abs(b - m)));
        int[] out = new int[arr.length];
        for (int i = 0; i < arr.length; i++) out[i] = boxed[i];
        return out;
    }
}
