class Solution {
    public int[] rearrangeAlternating(int[] arr) {
        int n = arr.length;
        for (int place = 0; place < n; place++) {
            boolean wantNonneg = place % 2 == 0;
            int found = -1;
            for (int j = place; j < n; j++) {
                if ((arr[j] >= 0) == wantNonneg) {
                    found = j;
                    break;
                }
            }
            if (found == -1) break;
            int value = arr[place];
            arr[place] = arr[found];
            arr[found] = value;
        }
        return arr;
    }
}
