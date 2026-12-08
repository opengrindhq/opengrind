class Solution {
    public boolean canFormArray(int[] arr, int[][] pieces) {
        Map<Integer, int[]> byFirst = new HashMap<>();
        for (int[] piece : pieces) {
            byFirst.put(piece[0], piece);
        }
        int i = 0;
        while (i < arr.length) {
            int[] piece = byFirst.get(arr[i]);
            if (piece == null) return false;
            for (int v : piece) {
                if (i >= arr.length || arr[i] != v) return false;
                i++;
            }
        }
        return true;
    }
}
