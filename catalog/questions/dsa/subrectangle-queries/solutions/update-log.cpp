#include <vector>
using namespace std;

class SubrectangleQueries {
public:
    SubrectangleQueries(vector<vector<int>>& rectangle) : start(rectangle) {}

    void updateSubrectangle(int row1, int col1, int row2, int col2, int newValue) {
        updates.push_back({row1, col1, row2, col2, newValue});
    }

    int getValue(int row, int col) {
        for (int i = (int)updates.size() - 1; i >= 0; i--) {
            const auto& [r1, c1, r2, c2, value] = updates[i];
            if (r1 <= row && row <= r2 && c1 <= col && col <= c2) return value;
        }
        return start[row][col];
    }

private:
    struct Update {
        int r1, c1, r2, c2, value;
    };
    vector<vector<int>> start;
    vector<Update> updates;
};
