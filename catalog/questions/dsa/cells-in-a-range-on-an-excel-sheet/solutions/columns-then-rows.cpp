class Solution {
public:
    vector<string> cellsInRange(string s) {
        vector<string> cells;
        for (char col = s[0]; col <= s[3]; col++) {
            for (int row = s[1] - '0'; row <= s[4] - '0'; row++) {
                cells.push_back(string(1, col) + to_string(row));
            }
        }
        return cells;
    }
};
