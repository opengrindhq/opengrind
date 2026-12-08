class Solution {
    public int countTurnedAway(int[] arr, int k) {
        HashSet<Integer> arrived = new HashSet<>();
        HashSet<Integer> seated = new HashSet<>();
        int turned = 0;
        for (int v : arr) {
            if (!arrived.contains(v)) {
                arrived.add(v);
                if (seated.size() < k) seated.add(v);
                else turned++;
            } else {
                seated.remove(v);
            }
        }
        return turned;
    }
}
