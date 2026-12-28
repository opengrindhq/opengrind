class Solution {
    public String toggleDoors(int n) {
        // '0' is closed and '1' is open. Door d sits at position d - 1.
        char[] doors = new char[n];
        Arrays.fill(doors, '0');
        for (int person = 1; person <= n; person++) {
            for (int door = person; door <= n; door += person) {
                doors[door - 1] = doors[door - 1] == '1' ? '0' : '1';
            }
        }
        return new String(doors);
    }
}
