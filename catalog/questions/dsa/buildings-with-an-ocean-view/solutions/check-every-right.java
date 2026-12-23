class Solution {
    public int[] oceanViewBuildings(int[] heights) {
        List<Integer> result = new ArrayList<>();
        for (int i = 0; i < heights.length; i++) {
            boolean hasView = true;
            for (int j = i + 1; j < heights.length; j++) {
                if (heights[j] >= heights[i]) {
                    hasView = false;
                    break;
                }
            }
            if (hasView) result.add(i);
        }
        int[] out = new int[result.size()];
        for (int k = 0; k < out.length; k++) out[k] = result.get(k);
        return out;
    }
}
