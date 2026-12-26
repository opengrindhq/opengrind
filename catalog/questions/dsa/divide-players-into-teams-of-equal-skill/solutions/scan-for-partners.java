class Solution {
    public long dividePlayers(int[] skill) {
        int teams = skill.length / 2;
        int everyone = 0;
        for (int s : skill) everyone += s;
        if (everyone % teams != 0) return -1;
        int target = everyone / teams;
        List<Integer> left = new ArrayList<>();
        for (int s : skill) left.add(s);
        long total = 0;
        while (!left.isEmpty()) {
            int player = left.remove(left.size() - 1);
            int need = target - player;
            int partner = -1;
            for (int k = 0; k < left.size(); k++) {
                if (left.get(k) == need) {
                    partner = k;
                    break;
                }
            }
            if (partner < 0) return -1;
            left.remove(partner);
            long product = (long) player * need;
            total += product;
        }
        return total;
    }
}
