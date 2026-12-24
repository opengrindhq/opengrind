#include <vector>
using namespace std;

class Vector2D {
    vector<vector<int>> rows;  // a copy: the object may outlive the vector it was given
    size_t row = 0, col = 0;

    // Move past rows with no values left, empty rows included.
    void skipFinished() {
        while (row < rows.size() && col == rows[row].size()) {
            row++;
            col = 0;
        }
    }

public:
    Vector2D(vector<vector<int>>& vec) : rows(vec) {}

    int next() {
        skipFinished();
        vector<int>& current = rows[row];
        int value = current[col];
        col++;
        return value;
    }

    bool hasNext() {
        skipFinished();
        return row < rows.size();
    }
};
