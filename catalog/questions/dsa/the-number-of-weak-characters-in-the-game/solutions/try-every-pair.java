class Solution {
    public int numberOfWeakCharacters(int[][] properties) {
        int weak = 0;
        for (int i = 0; i < properties.length; i++) {
            int attack = properties[i][0], defense = properties[i][1];
            for (int j = 0; j < properties.length; j++) {
                int otherAttack = properties[j][0], otherDefense = properties[j][1];
                if (otherAttack > attack && otherDefense > defense) {
                    weak++; // one winner is enough, so stop looking
                    break;
                }
            }
        }
        return weak;
    }
}
