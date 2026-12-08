class Solution {
    public int[] oceanViewBuildings(int[] heights) {
        List<Integer> result = new ArrayList<>();
        int tallest = 0;
        for (int i = heights.length - 1; i >= 0; i--) {
            if (heights[i] > tallest) {
                result.add(i);
                tallest = heights[i];
            }
        }
        Collections.reverse(result);
        int[] out = new int[result.size()];
        for (int k = 0; k < out.length; k++) out[k] = result.get(k);
        return out;
    }
}
