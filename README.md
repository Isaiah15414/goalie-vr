# Goalie VR

_Final project submission for IMDM101_

![Picture](Assets/Scenes/GameScene/screenshot.png)

## Introduction

Adapted from our first game, Drag Ball, you play as a goalie and block soccer balls rather than trying to shoot them. Balls will shoot in a random direction and height, so use your reflexes to block them with your controllers and earn points for each ball you block.

## Methodology

The ball's direction and height are chosen randomly based on the angle between the position of the goal posts and the position of the ball. The ball's position is also chosen randomly based on the total length of the goal, so it's harder to predict where the ball will shoot.

Collisions are placed over the XR controllers which interact with the ball so it bounces away on contact.

## Roadmap

- [x] Random ball spawn and shooting trajectory
- [x] Ball blocking with controllers
- [x] Ball catching and glove models
- [x] Points per blocked/caught ball
- [ ] Difficulty scaling
- [ ] Main menu
