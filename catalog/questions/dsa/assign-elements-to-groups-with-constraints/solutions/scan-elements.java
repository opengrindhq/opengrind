class Solution {
    public int[] assignElements(int[] groups, int[] elements) {
        // out[i]: -1 until an element fits group i
        int[] out = new int[groups.length];
        Arrays.fill(out, -1);
        for (int i = 0; i < groups.length; i++) {
            for (int j = 0; j < elements.length; j++) {
                int rest = groups[i] % elements[j];
                if (rest == 0) {
                    out[i] = j;
                    break;
                }
            }
        }
        return out;
    }
}
