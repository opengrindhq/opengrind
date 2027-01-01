class Solution {
    public int countTurnedAway(int[] arr, int k) {
        List<Integer> seated = new ArrayList<>();
        int turned = 0;
        for (int i = 0; i < arr.length; i++) {
            int v = arr[i];
            boolean arrived = false;
            int checked = 0;
            for (int j = 0; j < i; j++) {
                checked++;
                if (arr[j] == v) {
                    arrived = true;
                    break;
                }
            }
            if (!arrived) {
                if (seated.size() < k) seated.add(v);
                else turned++;
            } else {
                seated.remove(Integer.valueOf(v));
            }
        }
        return turned;
    }
}
