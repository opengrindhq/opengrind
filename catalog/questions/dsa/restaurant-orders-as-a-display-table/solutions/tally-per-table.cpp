#include <map>
#include <set>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<string>> displayTable(vector<vector<string>>& orders) {
        set<string> foods;  // a set keeps its names sorted
        for (auto& order : orders) foods.insert(order[2]);
        vector<string> items(foods.begin(), foods.end());
        map<string, int> column;
        for (int c = 0; c < (int)items.size(); c++) column[items[c]] = c;
        // Table number -> one count per item, in column order. The map keeps its numbers sorted.
        map<int, vector<int>> tallies;
        for (auto& order : orders) {
            int number = stoi(order[1]);
            vector<int>& row = tallies[number];
            if (row.empty()) row.assign(items.size(), 0);
            int c = column[order[2]];
            row[c]++;
        }
        vector<vector<string>> rows;
        vector<string> header{"Table"};
        header.insert(header.end(), items.begin(), items.end());
        rows.push_back(header);
        for (auto& entry : tallies) {
            vector<string> line{to_string(entry.first)};
            for (int count : entry.second) line.push_back(to_string(count));
            rows.push_back(line);
        }
        return rows;
    }
};
