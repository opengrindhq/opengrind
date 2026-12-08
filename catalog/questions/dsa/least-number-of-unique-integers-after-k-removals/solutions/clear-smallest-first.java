class Solution {
    public int findLeastNumOfUniqueInts(int[] arr, int k) {
        HashMap<Integer, Integer> counts = new HashMap<>();
        for (int x : arr) {
            counts.merge(x, 1, Integer::sum);
        }
        int[] sizes = new int[counts.size()];
        int i = 0;
        for (int c : counts.values()) {
            sizes[i++] = c;
        }
        Arrays.sort(sizes);
        int unique = sizes.length;
        for (int size : sizes) {
            if (size > k) {
                break;
            }
            k -= size;
            unique--;
        }
        return unique;
    }
}
