class Solution {
    public int[] intersectionOfThree(int[] arr1, int[] arr2, int[] arr3) {
        List<Integer> result = new ArrayList<>();
        for (int x : arr1) {
            boolean found = false;
            for (int y : arr2) {
                for (int z : arr3) {
                    if (x == y && y == z) found = true;
                }
            }
            if (found) result.add(x);
        }
        int[] out = new int[result.size()];
        for (int t = 0; t < out.length; t++) {
            out[t] = result.get(t);
        }
        return out;
    }
}
