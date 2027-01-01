class Solution {
    public int criticalBlocks(String top, String bottom) {
        String[] rows = {top, bottom};
        int count = 0;
        for (int c = 1; c < top.length() - 1; c++) {
            for (int r = 0; r < 2; r++) {
                // own: the block and its two side neighbours; facing: the three blocks across from them
                boolean own = rows[r].startsWith("...", c - 1);
                boolean facing = rows[1 - r].startsWith("x.x", c - 1);
                if (own && facing) count++;
            }
        }
        return count;
    }
}
