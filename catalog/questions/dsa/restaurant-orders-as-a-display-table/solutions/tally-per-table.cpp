#include <map>
#include <set>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<string>> displayTable(vector<vector<string>>& orders) {
        set<string> foodSet;
        for (auto& order : orders) foodSet.insert(order[2]);
        vector<string> items(foodSet.begin(), foodSet.end());
        map<string, int> column;
        for (int c = 0; c < (int)items.size(); c++) column[items[c]] = c;
        // Table number -> one count per item, in column order.
        map<int, vector<int>> tallies;
        for (auto& order : orders) {
            vector<int>& row = tallies[stoi(order[1])];
            if (row.empty()) row.assign(items.size(), 0);
            row[column[order[2]]]++;
        }
        vector<string> header{"Table"};
        header.insert(header.end(), items.begin(), items.end());
        vector<vector<string>> rows{header};
        for (auto& entry : tallies) {
            vector<string> line{to_string(entry.first)};
            for (int count : entry.second) line.push_back(to_string(count));
            rows.push_back(line);
        }
        return rows;
    }
};
