#include <map>
#include <utility>
#include <vector>
using namespace std;

class SparseMatrix {
public:
    SparseMatrix(int rows, int cols, vector<vector<int>>& entries) {
        for (auto& e : entries) values[{e[0], e[1]}] = e[2];
    }

    vector<vector<int>> add(vector<vector<int>>& other) {
        map<pair<int, int>, int> sums = values;  // a copy, so the stored matrix never changes
        for (auto& e : other) sums[{e[0], e[1]}] += e[2];
        return triples(sums);
    }

    vector<vector<int>> multiply(vector<vector<int>>& other, int otherCols) {
        map<int, vector<pair<int, int>>> byRow = groupByRow(other);
        map<pair<int, int>, int> total;
        for (auto& [pos, a] : values) {
            auto [i, k] = pos;
            for (auto& [j, b] : byRow[k]) {  // the only entries that a value in column k meets
                int product = a * b;
                total[{i, j}] += product;
            }
        }
        return triples(total);
    }

private:
    map<pair<int, int>, int> values;

    static map<int, vector<pair<int, int>>> groupByRow(vector<vector<int>>& other) {
        map<int, vector<pair<int, int>>> grouped;
        for (auto& e : other) grouped[e[0]].push_back({e[1], e[2]});
        return grouped;
    }

    static vector<vector<int>> triples(const map<pair<int, int>, int>& total) {
        vector<vector<int>> kept;  // the map is walked in order of row, then column
        for (auto& [pos, v] : total)
            if (v != 0) kept.push_back({pos.first, pos.second, v});
        return kept;
    }
};
