class Solution {
    private Integer at(int[] values, int i) {
        try {
            return values[i];
        } catch (ArrayIndexOutOfBoundsException e) {
            return null;
        }
    }

    public int containsValue(int[] values, int k) {
        int i = 0;
        Integer value;
        while (true) {
            value = at(values, i);
            if (value == null || value >= k) break;
            i += 1;
        }
        return (value != null && value == k) ? 1 : 0;
    }
}
