class Solution {
    public int[] oceanViewBuildings(int[] heights) {
        List<Integer> result = new ArrayList<>();
        int tallestRight = 0;
        for (int i = heights.length - 1; i >= 0; i--) {
            if (heights[i] > tallestRight) {
                result.add(i);
                tallestRight = heights[i];
            }
        }
        Collections.reverse(result);
        int[] out = new int[result.size()];
        for (int k = 0; k < out.length; k++) out[k] = result.get(k);
        return out;
    }
}
