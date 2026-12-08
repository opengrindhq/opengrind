class Solution {
    public int[] firstTerms(int x) {
        int[] result = new int[x];
        int count = 0;
        for (int n = 0; count < x; n++) {
            int value = 3 * n + 2;
            if (value % 4 != 0) result[count++] = value;
        }
        return result;
    }
}
