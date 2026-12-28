class Solution {
    public long countOptions(int[] pants, int[] shirts, int[] shoes, int[] skirts, int budget) {
        long ways = 0;
        for (int p : pants)
            for (int s : shirts)
                for (int h : shoes)
                    for (int k : skirts) {
                        int total = p + s + h + k;
                        if (total <= budget) ways++;
                    }
        return ways;
    }
}
