class Solution {
    public int findContentChildren(int[] g, int[] s) {
        int[] needs = g.clone();
        int[] sizes = s.clone();
        Arrays.sort(needs);
        Arrays.sort(sizes);
        int child = 0;
        for (int size : sizes) {
            if (child < needs.length && size >= needs[child]) {
                child++;
            }
        }
        return child;
    }
}
