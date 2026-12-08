class Solution {
    public String toggleDoors(int n) {
        char[] doors = new char[n];
        Arrays.fill(doors, '0');
        for (int i = 1; i * i <= n; i++) {
            doors[i * i - 1] = '1';
        }
        return new String(doors);
    }
}
