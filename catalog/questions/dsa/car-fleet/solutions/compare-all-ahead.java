class Solution {
    public int carFleet(int target, int[] position, int[] speed) {
        int n = position.length;
        int fleets = 0;
        for (int i = 0; i < n; i++) {
            long dist = target - position[i], spd = speed[i];
            boolean joins = false;
            for (int j = 0; j < n; j++) {
                long frontDist = target - position[j], frontSpeed = speed[j];
                // Car j is in front and arrives at or after car i: car i ends up in its fleet.
                if (position[j] > position[i] && frontDist * spd >= dist * frontSpeed) {
                    joins = true;
                    break;
                }
            }
            if (!joins) fleets++;
        }
        return fleets;
    }
}
