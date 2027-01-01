class Solution {
public:
    vector<string> cellsInRange(string s) {
        int firstCol = s[0], firstRow = s[1] - '0';
        int lastCol = s[3], lastRow = s[4] - '0';
        vector<string> cells;
        for (int col = firstCol; col <= lastCol; col++) {
            string letter(1, (char)col);
            for (int row = firstRow; row <= lastRow; row++) {
                string cell = letter + to_string(row);
                cells.push_back(cell);
            }
        }
        return cells;
    }
};
