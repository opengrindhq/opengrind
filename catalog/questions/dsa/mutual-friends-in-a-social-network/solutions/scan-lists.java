class Solution {
    public int[] commonFriends(int[][] friends, int a, int b) {
        List<Integer> out = new ArrayList<>();
        for (int x : friends[a]) {
            for (int y : friends[b]) {
                if (y == x) {
                    out.add(x);
                    break;
                }
            }
        }
        Collections.sort(out);
        int[] result = new int[out.size()];
        for (int i = 0; i < result.length; i++) result[i] = out.get(i);
        return result;
    }
}
