#include <vector>
using namespace std;

class Solution {
public:
    double maxAverageRatio(vector<vector<int>>& classes, int extraStudents) {
        int n = classes.size();
        vector<int> passes(n), totals(n);
        vector<double> ratios(n), raised(n);
        for (int i = 0; i < n; i++) {
            passes[i] = classes[i][0];
            totals[i] = classes[i][1];
            ratios[i] = (double)passes[i] / totals[i];
        }
        for (int k = 0; k < extraStudents; k++) {
            int best = 0;  // the class whose ratio would rise the most
            for (int i = 0; i < n; i++) {
                // What this class's ratio would be with this student in it.
                raised[i] = (double)(passes[i] + 1) / (totals[i] + 1);
                if (raised[i] - ratios[i] > raised[best] - ratios[best]) best = i;
            }
            passes[best]++;
            totals[best]++;
            ratios[best] = raised[best];
        }
        double average = 0;
        for (double ratio : ratios) average += ratio / n;
        return average;
    }
};
