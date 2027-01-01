class Solution {
public:
    vector<string> cellsInRange(string s) {
        int firstCol = s[0], firstRow = s[1] - '0';
        int lastCol = s[3], lastRow = s[4] - '0';
        vector<string> cells;
        for (int row = firstRow; row <= lastRow; row++) {
            for (int col = firstCol; col <= lastCol; col++) {
                string letter(1, (char)col);
                string cell = letter + to_string(row);
                cells.push_back(cell);
            }
        }
        // Sorting as text works because every cell is one letter and one digit.
        vector<string> ordered = cells;
        sort(ordered.begin(), ordered.end());
        return ordered;
    }
};
