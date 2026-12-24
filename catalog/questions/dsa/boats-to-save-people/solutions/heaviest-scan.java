class Solution {
    public int numRescueBoats(int[] people, int limit) {
        int[] weights = people.clone();
        Arrays.sort(weights);
        List<Integer> left = new ArrayList<>();
        for (int i = weights.length - 1; i >= 0; i--) left.add(weights[i]);
        int boats = 0;
        while (!left.isEmpty()) {
            int heaviest = left.remove(0);
            int partner = -1;
            for (int k = 0; k < left.size(); k++) {
                int together = heaviest + left.get(k);
                if (together <= limit) {
                    partner = k;
                    break;
                }
            }
            if (partner >= 0) left.remove(partner);
            boats++;
        }
        return boats;
    }
}
