Each row of `regatta_crews` is one crew. `crew_id` is unique and never NULL. `crew_name` is the name printed on the fixture list, and two crews may share the same name. Neither column is ever NULL.

Build every fixture of the league. A fixture is a pair of two different crews, where one crew plays at home and the other is away. Every pair of crews gives two fixtures, one with each crew at home. A crew never plays itself. Two different crews with the same name still play each other both ways.

Return the home crew's name as `home_crew` and the away crew's name as `away_crew`. If there is only one crew, or the table is empty, there are no fixtures and nothing is returned.

## Output

Two columns, `home_crew` then `away_crew`, with one row for each fixture. Order the rows by the home crew's id number ascending, then by the away crew's id number ascending. Names are not used for ordering.
