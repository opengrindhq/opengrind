class Solution {
    public int countCollisions(String directions) {
        // Replay the road: any neighboring pair that crashes now stops both cars, and a stopped car acts as S.
        char[] cars = directions.toCharArray();
        int total = 0;
        boolean changed = true;
        while (changed) {
            int found = 0;
            for (int i = 0; i + 1 < cars.length; i++) {
                if (cars[i] == 'R' && cars[i + 1] == 'L') {
                    found += 2;
                } else if ((cars[i] == 'R' && cars[i + 1] == 'S') || (cars[i] == 'S' && cars[i + 1] == 'L')) {
                    found += 1;
                } else {
                    continue;
                }
                cars[i] = cars[i + 1] = 'S';
            }
            total += found;
            changed = found > 0;
        }
        return total;
    }
}
