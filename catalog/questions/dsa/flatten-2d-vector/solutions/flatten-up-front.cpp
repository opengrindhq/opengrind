#include <vector>
using namespace std;

class Vector2D {
    vector<int> values;  // every value, in the order it comes out
    size_t pos = 0;

public:
    Vector2D(vector<vector<int>>& vec) {
        for (vector<int>& row : vec) {
            for (int value : row) {
                values.push_back(value);
            }
        }
    }

    int next() {
        int value = values[pos];
        pos++;
        return value;
    }

    bool hasNext() {
        return pos < values.size();
    }
};
