function countRoutes(locations, start, finish, fuel) {
    function walks(city, fuelLeft) {
        let total = city === finish ? 1 : 0; // the route that stops here
        for (let other = 0; other < locations.length; other++) {
            const cost = Math.abs(locations[city] - locations[other]);
            if (other !== city && cost <= fuelLeft) {
                total += walks(other, fuelLeft - cost);
            }
        }
        return total;
    }

    return walks(start, fuel) % 1000000007;
}
