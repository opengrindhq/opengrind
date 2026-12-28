import java.util.Arrays;

class Solution {
    public int[] resultArray(int[] nums) {
        // Each value is swapped for its position among the distinct values, so a Fenwick tree can index it.
        int n = nums.length;
        int[] vals = nums.clone();
        Arrays.sort(vals);
        int size = 0;
        for (int i = 0; i < n; i++) {
            if (size == 0 || vals[i] != vals[size - 1]) vals[size++] = vals[i];
        }
        int[] tree1 = new int[size + 1];
        int[] tree2 = new int[size + 1];
        int[] arr1 = new int[n];
        int[] arr2 = new int[n];
        int len1 = 0, len2 = 0;
        arr1[len1++] = nums[0];
        arr2[len2++] = nums[1];
        add(tree1, rank(vals, size, nums[0]), size);
        add(tree2, rank(vals, size, nums[1]), size);
        for (int i = 2; i < n; i++) {
            int x = nums[i];
            int r = rank(vals, size, x);
            int upto1 = countUpto(tree1, r);  // values in arr1 at or below x
            int upto2 = countUpto(tree2, r);
            int big1 = len1 - upto1;
            int big2 = len2 - upto2;
            if (big1 > big2 || (big1 == big2 && len1 <= len2)) {
                arr1[len1++] = x;
                add(tree1, r, size);
            } else {
                arr2[len2++] = x;
                add(tree2, r, size);
            }
        }
        int[] result = new int[n];
        System.arraycopy(arr1, 0, result, 0, len1);
        System.arraycopy(arr2, 0, result, len1, len2);
        return result;
    }

    private static int rank(int[] vals, int size, int x) {
        return Arrays.binarySearch(vals, 0, size, x) + 1;
    }

    private static void add(int[] tree, int block, int size) {
        for (; block <= size; block += block & -block) tree[block]++;
    }

    private static int countUpto(int[] tree, int block) {
        int total = 0;
        for (; block > 0; block -= block & -block) total += tree[block];
        return total;
    }
}
