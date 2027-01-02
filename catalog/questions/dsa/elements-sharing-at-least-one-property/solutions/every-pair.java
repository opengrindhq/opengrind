class Solution {
    public int[] sharedPropertyIds(int[][] elements) {
        int n = elements.length;
        boolean[] found = new boolean[n];
        for (int i = 0; i < n - 1; i++) {
            for (int j = i + 1; j < n; j++) {
                int[] a = elements[i];
                int[] b = elements[j];
                for (int p = 1; p <= 3; p++) {
                    if (a[p] == b[p]) {
                        found[i] = true;
                        found[j] = true;
                        break;
                    }
                }
            }
        }
        List<Integer> result = new ArrayList<>();
        for (int i = 0; i < n; i++) {
            if (found[i]) result.add(elements[i][0]);
        }
        Collections.sort(result);
        int[] out = new int[result.size()];
        for (int i = 0; i < out.length; i++) out[i] = result.get(i);
        return out;
    }
}
