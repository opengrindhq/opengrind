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
        map<pair<int, int>, int> total = values;
        for (auto& e : other) total[{e[0], e[1]}] += e[2];
        return triples(total);
    }

    vector<vector<int>> multiply(vector<vector<int>>& other, int otherCols) {
        map<int, vector<pair<int, int>>> byRow;
        for (auto& e : other) byRow[e[0]].push_back({e[1], e[2]});
        map<pair<int, int>, int> product;
        for (auto& [pos, v] : values)
            for (auto& [j, w] : byRow[pos.second])
                product[{pos.first, j}] += v * w;
        return triples(product);
    }

private:
    map<pair<int, int>, int> values;

    static vector<vector<int>> triples(const map<pair<int, int>, int>& m) {
        vector<vector<int>> out;
        for (auto& [pos, v] : m)
            if (v != 0) out.push_back({pos.first, pos.second, v});
        return out;
    }
};
